import { Component, OnInit, inject } from '@angular/core';
import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Store } from '@ngrx/store';
import { Observable } from 'rxjs';

import { Inventory } from '../../models/inventory';
import { InventoryDemoState } from '../../store/inventory-demo/inventory-demo.reducer';
import { loadInventory } from '../../store/inventory-demo/inventory-demo.actions';

@Component({
  selector: 'app-ngrx-demo',
  standalone: true,
  imports: [AsyncPipe, CurrencyPipe],
  templateUrl: './ngrx-demo.html',
  styleUrl: './ngrx-demo.css'
})
export class NgrxDemo implements OnInit {
  private readonly store = inject(
    Store<{ inventoryDemo: InventoryDemoState }>
  );

  inventory$: Observable<Inventory[]> = this.store.select(
    state => state.inventoryDemo.inventory
  );

  loading$: Observable<boolean> = this.store.select(
    state => state.inventoryDemo.loading
  );

  error$: Observable<string | null> = this.store.select(
    state => state.inventoryDemo.error
  );

  ngOnInit(): void {
    this.store.dispatch(loadInventory());
  }

  reloadInventory(): void {
    this.store.dispatch(loadInventory());
  }
}