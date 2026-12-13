
import { createReducer, on } from '@ngrx/store';

import {
  loadInventory,
  loadInventorySuccess,
  loadInventoryFailure
} from './inventory-demo.actions';

import { Inventory } from '../../models/inventory';

export interface InventoryDemoState {
  inventory: Inventory[];
  loading: boolean;
  error: string | null;
}

export const initialInventoryDemoState: InventoryDemoState = {
  inventory: [],
  loading: false,
  error: null
};

export const inventoryDemoReducer = createReducer(
  initialInventoryDemoState,

  on(loadInventory, state => ({
    ...state,
    loading: true,
    error: null
  })),

  on(loadInventorySuccess, (state, { inventory }) => ({
    ...state,
    inventory,
    loading: false,
    error: null
  })),

  on(loadInventoryFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  }))
);
