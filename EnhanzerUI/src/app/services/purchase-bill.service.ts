import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PurchaseBillService {
  private apiUrl = 'http://localhost:5000/api/purchasebill';

  constructor(private http: HttpClient) {}

  addPurchaseBillItem(item: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/add`, item);
  }

  getPurchaseBillItems(): Observable<any> {
    return this.http.get(`${this.apiUrl}/items`);
  }

  getLocations(): Observable<any> {
    return this.http.get(`${this.apiUrl}/locations`);
  }

  resetBillItems(): Observable<any> {
    return this.http.delete(`${this.apiUrl}/reset`);
  }
}
