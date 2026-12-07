
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnChanges,
  OnDestroy,
  AfterViewInit,
  DoCheck,
  AfterContentInit,
  AfterContentChecked,
  SimpleChanges
} from '@angular/core';

import { CurrencyPipe, DatePipe } from '@angular/common';


@Component({
  selector: 'app-product-card',
  standalone: true,
imports: [CurrencyPipe, DatePipe],  templateUrl: './product-card.html',
  styleUrl: './product-card.css'
})
export class ProductCard implements
  OnInit,
  OnChanges,
  DoCheck,
  AfterViewInit,
  AfterContentInit,
  AfterContentChecked,
  OnDestroy {

  @Input() productName = '';
  @Input() productPrice = 0;
  @Input() productCategory = '';
  @Input() productDescription = '';
  @Input() productImage = '';

  @Output() addToCart = new EventEmitter<string>();

  ngOnChanges(changes: SimpleChanges): void {
    console.log('Product input values changed:', changes);
  }

  ngOnInit(): void {
    console.log('ProductCard initialized:', this.productName);
  }

  ngDoCheck(): void {
    // Runs during Angular change detection.
  }

  ngAfterContentInit(): void {
    console.log('Projected content initialized:', this.productName);
  }

  ngAfterContentChecked(): void {
    // Runs whenever Angular checks projected content.
  }

  ngAfterViewInit(): void {
    console.log('ProductCard view initialized:', this.productName);
  }

  ngOnDestroy(): void {
    console.log('ProductCard destroyed:', this.productName);
  }

  onAddToCart(): void {
    this.addToCart.emit(this.productName);
  }
}
