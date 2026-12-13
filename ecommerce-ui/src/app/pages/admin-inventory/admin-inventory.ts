
import {
  Component,
  OnInit,
  computed,
  inject,
  signal
} from '@angular/core';

import { CurrencyPipe, DatePipe } from '@angular/common';

import { InventoryService } from '../../services/inventory';
import { Inventory } from '../../models/inventory';

type InventoryFilter = 'all' | 'low' | 'out';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './admin-inventory.html',
  styleUrl: './admin-inventory.css'
})
export class AdminInventory implements OnInit {
  private readonly inventoryService = inject(InventoryService);

  inventory = signal<Inventory[]>([]);
  filter = signal<InventoryFilter>('all');

  isLoading = signal(true);
  errorMessage = signal('');
  successMessage = signal('');

  adjustmentQuantities = signal<Record<number, number>>({});
  adjustingProductId = signal<number | null>(null);

  filteredInventory = computed(() => {
    const items = this.inventory();
    const selectedFilter = this.filter();

    if (selectedFilter === 'low') {
      return items.filter(item => item.isLowStock && !item.isOutOfStock);
    }

    if (selectedFilter === 'out') {
      return items.filter(item => item.isOutOfStock);
    }

    return items;
  });

  totalProducts = computed(() => this.inventory().length);

  lowStockCount = computed(
    () => this.inventory().filter(item => item.isLowStock && !item.isOutOfStock).length
  );

  outOfStockCount = computed(
    () => this.inventory().filter(item => item.isOutOfStock).length
  );

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.inventoryService.getInventory().subscribe({
      next: items => {
        this.inventory.set(items);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load inventory. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  setFilter(value: InventoryFilter): void {
    this.filter.set(value);
  }

  setQuantity(productId: number, value: string): void {
    const quantity = Number(value);

    this.adjustmentQuantities.update(current => ({
      ...current,
      [productId]: Number.isFinite(quantity) ? quantity : 0
    }));
  }

  adjustStock(productId: number, action: 'Increase' | 'Decrease'): void {
    const quantity = this.adjustmentQuantities()[productId] ?? 1;

    if (!Number.isInteger(quantity) || quantity <= 0) {
      this.errorMessage.set('Enter a valid quantity greater than zero.');
      this.successMessage.set('');
      return;
    }

    this.errorMessage.set('');
    this.successMessage.set('');
    this.adjustingProductId.set(productId);

    this.inventoryService.adjustStock(productId, {
      quantity,
      action,
      reason: 'Admin inventory adjustment'
    }).subscribe({
      next: updatedInventory => {
        this.inventory.update(items =>
          items.map(item =>
            item.productId === productId ? updatedInventory : item
          )
        );

        this.successMessage.set(
          `Stock successfully ${action === 'Increase' ? 'increased' : 'decreased'} for ${updatedInventory.productName}.`
        );

        this.adjustingProductId.set(null);
      },
      error: error => {
        this.errorMessage.set(
          error?.error?.message || 'Unable to adjust stock. Please try again.'
        );
        this.adjustingProductId.set(null);
      }
    });
  }
}
