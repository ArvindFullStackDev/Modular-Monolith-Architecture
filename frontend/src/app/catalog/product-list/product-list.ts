import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductsService, Product } from '../../services/products.service';
import { CategoriesService, Category } from '../../services/categories.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './product-list.html',
  styleUrls: ['./product-list.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  categories: Category[] = [];
  showForm = false;

  newProduct = { name: '', description: '', price: 0, imageUrl: '', stockQuantity: 0, categoryId: '' };

  constructor(
    private productsService: ProductsService,
    private categoriesService: CategoriesService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
    this.categoriesService.getAll().subscribe(c => this.categories = c);
  }

  loadProducts(): void {
    this.productsService.getAll().subscribe(p => this.products = p);
  }

  createProduct(): void {
    this.productsService.create(this.newProduct).subscribe(() => {
      this.loadProducts();
      this.showForm = false;
      this.newProduct = { name: '', description: '', price: 0, imageUrl: '', stockQuantity: 0, categoryId: '' };
    });
  }

  deleteProduct(id: string): void {
    if (confirm('Delete this product?')) {
      this.productsService.delete(id).subscribe(() => this.loadProducts());
    }
  }
}
