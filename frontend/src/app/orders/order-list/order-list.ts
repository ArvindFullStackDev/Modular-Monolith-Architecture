import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrdersService, Order } from '../../services/orders.service';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-list.html',
  styleUrls: ['./order-list.css']
})
export class OrderListComponent implements OnInit {
  orders: Order[] = [];
  selectedOrder: Order | null = null;

  constructor(private ordersService: OrdersService) {}

  ngOnInit(): void {
    this.ordersService.getAll().subscribe(o => this.orders = o);
  }

  viewDetails(order: Order): void {
    this.selectedOrder = order;
  }

  updateStatus(id: string, status: string): void {
    this.ordersService.updateStatus(id, status).subscribe(() => {
      this.ordersService.getAll().subscribe(o => {
        this.orders = o;
        this.selectedOrder = o.find(x => x.id === id) || null;
      });
    });
  }

  getStatusClass(status: string): string {
    const map: Record<string, string> = {
      Pending: 'badge-warning',
      Confirmed: 'badge-info',
      Shipped: 'badge-primary',
      Delivered: 'badge-success',
      Cancelled: 'badge-danger'
    };
    return map[status] || 'badge-secondary';
  }
}
