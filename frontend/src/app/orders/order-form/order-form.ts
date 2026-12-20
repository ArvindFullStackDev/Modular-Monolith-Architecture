import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { OrdersService } from '../../services/orders.service';
import { ProductsService, Product } from '../../services/products.service';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './order-form.html',
  styleUrls: ['./order-form.css']
})
export class OrderFormComponent implements OnInit {
  customerName = '';
  customerEmail = '';
  shippingAddress = '';
  products: Product[] = [];
  selectedItems: { productId: string; productName: string; unitPrice: number; quantity: number }[] = [];
  error = '';
  success = false;

  constructor(
    private ordersService: OrdersService,
    private productsService: ProductsService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.productsService.getAll().subscribe(p => this.products = p);
  }

  addItem(): void {
    this.selectedItems.push({ productId: '', productName: '', unitPrice: 0, quantity: 1 });
  }

  removeItem(index: number): void {
    this.selectedItems.splice(index, 1);
  }

  onProductSelect(index: number): void {
    const product = this.products.find(p => p.id === this.selectedItems[index].productId);
    if (product) {
      this.selectedItems[index].productName = product.name;
      this.selectedItems[index].unitPrice = product.price;
    }
  }

  submit(): void {
    if (!this.selectedItems.length) {
      this.error = 'Add at least one item.';
      return;
    }
    this.ordersService.create({
      customerName: this.customerName,
      customerEmail: this.customerEmail,
      shippingAddress: this.shippingAddress,
      items: this.selectedItems.map(i => ({
        productId: i.productId,
        productName: i.productName,
        unitPrice: i.unitPrice,
        quantity: i.quantity
      }))
    }).subscribe({
      next: () => this.router.navigate(['/orders']),
      error: (err) => this.error = 'Failed to create order.'
    });
  }
}
