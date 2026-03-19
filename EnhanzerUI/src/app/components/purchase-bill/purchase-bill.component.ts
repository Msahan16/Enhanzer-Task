import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { PurchaseBillService } from '../../services/purchase-bill.service';
import { AuthService } from '../../services/auth.service';

interface BillItem {
  id?: number;
  item: string;
  batch: string;
  standardCost: number;
  standardPrice: number;
  quantity: number;
  discount: number;
  totalCost: number;
  totalSelling: number;
}

@Component({
  selector: 'app-purchase-bill',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './purchase-bill.component.html',
  styleUrl: './purchase-bill.component.css'
})
export class PurchaseBillComponent implements OnInit {
  // Form data
  selectedItem: string = '';
  selectedBatch: string = '';
  standardCost: number = 0;
  standardPrice: number = 0;
  quantity: number = 1;
  discount: number = 0;

  // Lists
  items: string[] = ['Mango', 'Apple', 'Banana', 'Orange', 'Grapes', 'Kiwi', 'Strawberry'];
  batches: any[] = [];
  billItems: BillItem[] = [];
  filteredItems: string[] = [];

  // Summary
  totalItems: number = 0;
  totalQuantity: number = 0;

  // UI state
  isLoading: boolean = false;
  errorMessage: string = '';
  successMessage: string = '';
  showItemDropdown: boolean = false;

  constructor(
    private purchaseBillService: PurchaseBillService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadLocations();
    this.loadPurchaseBillItems();
  }

  loadLocations(): void {
    this.purchaseBillService.getLocations().subscribe({
      next: (response) => {
        if (response.success) {
          this.batches = response.locations;
        }
      },
      error: (error) => {
        console.error('Error loading locations:', error);
      }
    });
  }

  loadPurchaseBillItems(): void {
    this.purchaseBillService.getPurchaseBillItems().subscribe({
      next: (response) => {
        if (response.success) {
          this.billItems = response.items;
          this.totalItems = response.totalItems;
          this.totalQuantity = response.totalQuantity;
        }
      },
      error: (error) => {
        console.error('Error loading purchase bill items:', error);
      }
    });
  }

  onItemInput(value: string): void {
    this.selectedItem = value;
    if (value.trim().length > 0) {
      this.filteredItems = this.items.filter(item =>
        item.toLowerCase().includes(value.toLowerCase())
      );
      this.showItemDropdown = true;
    } else {
      this.filteredItems = [];
      this.showItemDropdown = false;
    }
  }

  selectItem(item: string): void {
    this.selectedItem = item;
    this.showItemDropdown = false;
    this.filteredItems = [];
  }

  calculateTotals(): { totalCost: number; totalSelling: number } {
    const discountAmount = (this.standardCost * this.quantity) * (this.discount / 100);
    const totalCost = (this.standardCost * this.quantity) - discountAmount;
    const totalSelling = this.standardPrice * this.quantity;

    return { totalCost, totalSelling };
  }

  addItem(): void {
    if (!this.selectedItem || !this.selectedBatch || this.standardCost <= 0 || this.standardPrice <= 0 || this.quantity <= 0) {
      this.errorMessage = 'Please fill all fields with valid values';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const { totalCost, totalSelling } = this.calculateTotals();

    const newItem = {
      item: this.selectedItem,
      batch: this.selectedBatch,
      standardCost: this.standardCost,
      standardPrice: this.standardPrice,
      quantity: this.quantity,
      discount: this.discount,
      totalCost: totalCost,
      totalSelling: totalSelling
    };

    this.purchaseBillService.addPurchaseBillItem(newItem).subscribe({
      next: (response) => {
        if (response.success) {
          this.successMessage = 'Item added successfully';
          this.resetForm();
          this.loadPurchaseBillItems();
          setTimeout(() => {
            this.successMessage = '';
          }, 3000);
        }
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = error.error?.message || 'Error adding item';
        this.isLoading = false;
      }
    });
  }

  resetForm(): void {
    this.selectedItem = '';
    this.selectedBatch = '';
    this.standardCost = 0;
    this.standardPrice = 0;
    this.quantity = 1;
    this.discount = 0;
    this.filteredItems = [];
    this.showItemDropdown = false;
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  resetBill(): void {
    if (confirm('Are you sure you want to clear all items?')) {
      this.purchaseBillService.resetBillItems().subscribe({
        next: (response) => {
          if (response.success) {
            this.billItems = [];
            this.totalItems = 0;
            this.totalQuantity = 0;
            this.successMessage = 'Bill cleared successfully';
            setTimeout(() => {
              this.successMessage = '';
            }, 3000);
          }
        },
        error: (error) => {
          this.errorMessage = error.error?.message || 'Error clearing bill';
        }
      });
    }
  }

  closeDropdown(): void {
    setTimeout(() => {
      this.showItemDropdown = false;
    }, 200);
  }
}
