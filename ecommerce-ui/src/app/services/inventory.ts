import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Inventory, AdjustStock } from '../models/inventory';

@Injectable({
  providedIn: 'root'
})
export class InventoryService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = 'http://localhost:5271/api/Inventory';

  getInventory(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(this.apiUrl);
  }

  getLowStock(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(`${this.apiUrl}/low-stock`);
  }

  getOutOfStock(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(`${this.apiUrl}/out-of-stock`);
  }

  adjustStock(
    productId: number,
    adjustment: AdjustStock
  ): Observable<Inventory> {
    return this.http.put<Inventory>(
      `${this.apiUrl}/product/${productId}/adjust`,
      adjustment
    );
  }
}