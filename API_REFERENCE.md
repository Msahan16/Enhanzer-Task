# API Reference & Contract

## Base URL
```
http://localhost:5000/api
```

## Authentication Controller

### Login
Authenticates a user with email and password. On success, retrieves user locations from external API and stores them in the database.

**Endpoint**: `POST /auth/login`

**Headers**:
```
Content-Type: application/json
```

**Request Body**:
```json
{
  "email": "info@enhanzer.com",
  "password": "Welcome#3"
}
```

**Success Response (200)**:
```json
{
  "success": true,
  "message": "Login successful"
}
```

**Error Response (401)**:
```json
{
  "success": false,
  "message": "Invalid credentials"
}
```

**External API Integration**:
The login endpoint calls:
```
POST https://ez-staging-api.azurewebsites.net/api/External_Api/POS_Api/Invoke
```

With request:
```json
{
  "API_Action": "GetLoginData",
  "Device_Id": "D001",
  "Sync_Time": "",
  "Company_Code": "info@enhanzer.com",
  "API_Body": {
    "Username": "info@enhanzer.com",
    "Pw": "Welcome#3"
  }
}
```

Expected response contains `User_Locations` array with `Location_Code` and `Location_Name`.

---

## Purchase Bill Controller

### Add Purchase Bill Item
Adds a new purchase item to the bill with automatic cost calculations.

**Endpoint**: `POST /purchasebill/add`

**Headers**:
```
Content-Type: application/json
```

**Request Body**:
```json
{
  "item": "Mango",
  "batch": "Location1",
  "standardCost": 100,
  "standardPrice": 150,
  "quantity": 5,
  "discount": 20
}
```

**Request Fields**:
| Field | Type | Description |
|-------|------|-------------|
| item | string | Item name (required) |
| batch | string | Batch/Location name (required) |
| standardCost | decimal | Cost per unit (required) |
| standardPrice | decimal | Price per unit (required) |
| quantity | integer | Number of units (required) |
| discount | decimal | Discount percentage (0-100) |

**Success Response (200)**:
```json
{
  "success": true,
  "message": "Item added successfully",
  "id": 1
}
```

**Error Response (400)**:
```json
{
  "success": false,
  "message": "Error message here"
}
```

**Cost Calculation Formula**:
```
Total Cost = (Standard Cost × Quantity) - (Discount% of (Standard Cost × Quantity))
Total Selling = Standard Price × Quantity
```

**Example Calculation**:
```
Input:
  standardCost: 100
  quantity: 5
  discount: 20

Calculation:
  Base Cost = 100 × 5 = 500
  Discount Amount = 500 × (20/100) = 100
  
Output:
  totalCost: 400
  totalSelling: 750
```

---

### Get All Purchase Bill Items
Retrieves all purchase bill items added so far, along with summary statistics.

**Endpoint**: `GET /purchasebill/items`

**Success Response (200)**:
```json
{
  "success": true,
  "items": [
    {
      "id": 1,
      "item": "Mango",
      "batch": "Location1",
      "standardCost": 100,
      "standardPrice": 150,
      "quantity": 5,
      "discount": 20,
      "totalCost": 400,
      "totalSelling": 750,
      "createdAt": "2024-03-19T10:30:00"
    }
  ],
  "totalItems": 1,
  "totalQuantity": 5
}
```

**Response Fields**:
| Field | Type | Description |
|-------|------|-------------|
| items | array | List of purchase bill items |
| totalItems | integer | Count of items in the list |
| totalQuantity | integer | Sum of all quantities |

---

### Get All Locations
Retrieves all locations stored from the last successful login.

**Endpoint**: `GET /purchasebill/locations`

**Success Response (200)**:
```json
{
  "success": true,
  "locations": [
    {
      "id": 1,
      "locationCode": "L001",
      "locationName": "Main Store",
      "createdAt": "2024-03-19T10:15:00"
    },
    {
      "id": 2,
      "locationCode": "L002",
      "locationName": "Branch1",
      "createdAt": "2024-03-19T10:15:00"
    }
  ]
}
```

**Location Fields**:
| Field | Type | Description |
|-------|------|-------------|
| id | integer | Location ID |
| locationCode | string | Location code from API |
| locationName | string | Location name for display |
| createdAt | datetime | When fetched from external API |

---

### Reset/Clear All Items
Clears all purchase bill items from the database.

**Endpoint**: `DELETE /purchasebill/reset`

**Success Response (200)**:
```json
{
  "success": true,
  "message": "Bill items reset"
}
```

**Error Response (400)**:
```json
{
  "success": false,
  "message": "Error message here"
}
```

---

## Database Models

### LocationDetail
Stores user location information from the login API response.

```sql
CREATE TABLE LocationDetails (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    LocationCode VARCHAR(50) NOT NULL,
    LocationName VARCHAR(100) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

### PurchaseBillItem
Stores individual purchase bill items with calculated values.

```sql
CREATE TABLE PurchaseBillItems (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Item VARCHAR(100) NOT NULL,
    Batch VARCHAR(100) NOT NULL,
    StandardCost DECIMAL(10, 2) NOT NULL,
    StandardPrice DECIMAL(10, 2) NOT NULL,
    Quantity INT NOT NULL,
    Discount DECIMAL(10, 2) NOT NULL,
    TotalCost DECIMAL(10, 2) NOT NULL,
    TotalSelling DECIMAL(10, 2) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

---

## Error Codes

| Code | Meaning | Description |
|------|---------|-------------|
| 200 | OK | Request successful |
| 400 | Bad Request | Invalid request data |
| 401 | Unauthorized | Invalid credentials |
| 500 | Server Error | Internal server error |

---

## Testing with curl

### Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "info@enhanzer.com",
    "password": "Welcome#3"
  }'
```

### Add Item
```bash
curl -X POST http://localhost:5000/api/purchasebill/add \
  -H "Content-Type: application/json" \
  -d '{
    "item": "Mango",
    "batch": "Location1",
    "standardCost": 100,
    "standardPrice": 150,
    "quantity": 5,
    "discount": 20
  }'
```

### Get Items
```bash
curl -X GET http://localhost:5000/api/purchasebill/items
```

### Get Locations
```bash
curl -X GET http://localhost:5000/api/purchasebill/locations
```

### Reset Bill
```bash
curl -X DELETE http://localhost:5000/api/purchasebill/reset
```

---

## Notes

- All timestamps are in UTC format
- Decimal values support 2 decimal places
- CORS is enabled for `http://localhost:4200` only
- External API calls use HTTPS
- Database constraints: 
  - Item names max 100 characters
  - Batch names max 100 characters
  - Discount must be 0-100 percentage
