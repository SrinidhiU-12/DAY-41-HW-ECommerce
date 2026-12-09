// // // import { TestBed } from '@angular/core/testing';
// // // import { Product } from './product';

// // // describe('Product', () => {
// // //   let service: Product;

// // //   beforeEach(() => {
// // //     TestBed.configureTestingModule({});
// // //     service = TestBed.inject(Product);
// // //   });

// // //   it('should be created', () => {
// // //     expect(service).toBeTruthy();
// // //   });
// // // });

// // import { TestBed } from '@angular/core/testing';
// // import { provideHttpClient } from '@angular/common/http';
// // import { ProductService } from './product';

// // describe('ProductService', () => {
// //   let service: ProductService;

// //   beforeEach(() => {
// //     TestBed.configureTestingModule({
// //       providers: [provideHttpClient()]
// //     });

// //     service = TestBed.inject(ProductService);
// //   });

// //   it('should be created', () => {
// //     expect(service).toBeTruthy();
// //   });
// // });



// import { TestBed } from '@angular/core/testing';
// import { provideHttpClient } from '@angular/common/http';
// import {
//   HttpTestingController,
//   provideHttpClientTesting
// } from '@angular/common/http/testing';

// import { ProductService } from './product';
// import type { Product } from '../models/product.model';

// describe('ProductService', () => {
//   let service: ProductService;
//   let httpMock: HttpTestingController;

//   const apiUrl = 'http://localhost:5271/api/products';

//   const mockProducts: Product[] = [
//     {
//       productId: 1,
//       productName: 'Wireless Headphones',
//       description: 'Bluetooth headphones', 
      
//       price: 2499,
//       categoryId: 1,
//       categoryName: 'Electronics',
//       isActive: true
//     },
//     {
//       productId: 2,
//       productName: 'Running Shoes',
//       description: 'Comfortable sports shoes',
//       price: 1999,
//       categoryId: 2,
//       categoryName: 'Fashion',
//       isActive: true
//     }
//   ];

//   beforeEach(() => {
//     TestBed.configureTestingModule({
//       providers: [
//         provideHttpClient(),
//         provideHttpClientTesting()
//       ]
//     });

//     service = TestBed.inject(ProductService);
//     httpMock = TestBed.inject(HttpTestingController);
//   });

//   afterEach(() => {
//     httpMock.verify();
//   });

//   it('should be created', () => {
//     expect(service).toBeTruthy();
//   });

//   it('should fetch all products', () => {
//     service.getProducts().subscribe(products => {
//       expect(products.length).toBe(2);
//       expect(products).toEqual(mockProducts);
//     });

//     const request = httpMock.expectOne(apiUrl);

//     expect(request.request.method).toBe('GET');
//     request.flush(mockProducts);
//   });

//   it('should fetch a product by ID', () => {
//     service.getProductById(1).subscribe(product => {
//       expect(product).toEqual(mockProducts[0]);
//     });

//     const request = httpMock.expectOne(`${apiUrl}/1`);

//     expect(request.request.method).toBe('GET');
//     request.flush(mockProducts[0]);
//   });

//   it('should create a product', () => {
//     const newProduct = {
//       productName: 'Smart Watch',
//       description: 'Fitness tracking watch',
//       price: 2999,
//       categoryId: 1
//     };

//     const createdProduct: Product = {
//       productId: 3,
//       ...newProduct,
//       categoryName: 'Electronics',
//       isActive: true
//     };

//     service.createProduct(newProduct).subscribe(product => {
//       expect(product).toEqual(createdProduct);
//     });

//     const request = httpMock.expectOne(apiUrl);

//     expect(request.request.method).toBe('POST');
//     expect(request.request.body).toEqual(newProduct);
//     request.flush(createdProduct);
//   });

//   it('should update a product', () => {
//     const updatedProduct = {
//       productName: 'Updated Headphones',
//       description: 'Updated Bluetooth headphones',
//       price: 2799,
//       categoryId: 1,
//       isActive: true
//     };

//     const response: Product = {
//       productId: 1,
//       ...updatedProduct,
//       categoryName: 'Electronics'
//     };

//     service.updateProduct(1, updatedProduct).subscribe(product => {
//       expect(product).toEqual(response);
//     });

//     const request = httpMock.expectOne(`${apiUrl}/1`);

//     expect(request.request.method).toBe('PUT');
//     expect(request.request.body).toEqual(updatedProduct);
//     request.flush(response);
//   });

//   it('should delete a product', () => {
//     service.deleteProduct(1).subscribe(response => {
//       expect(response).toBeNull();
//     });

//     const request = httpMock.expectOne(`${apiUrl}/1`);

//     expect(request.request.method).toBe('DELETE');
//     request.flush(null);
//   });
// }); 


import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { ProductService } from './product';
import type { Product } from '../models/product.model';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5271/api/products';

  const mockProducts: Product[] = [
    {
      productId: 1,
      productName: 'Wireless Headphones',
      description: 'Bluetooth headphones',
      price: 2499,
      categoryId: 1,
      categoryName: 'Electronics',
      isActive: true,
      imageUrl: null,
      createdAt: '2026-12-09T10:00:00Z'
    },
    {
      productId: 2,
      productName: 'Running Shoes',
      description: 'Comfortable sports shoes',
      price: 1999,
      categoryId: 2,
      categoryName: 'Fashion',
      isActive: true,
      imageUrl: null,
      createdAt: '2026-12-09T11:00:00Z'
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all products', () => {
    service.getProducts().subscribe(products => {
      expect(products.length).toBe(2);
      expect(products).toEqual(mockProducts);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');
    request.flush(mockProducts);
  });

  it('should fetch a product by ID', () => {
    service.getProductById(1).subscribe(product => {
      expect(product).toEqual(mockProducts[0]);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');
    request.flush(mockProducts[0]);
  });

  it('should create a product', () => {
    const newProduct = {
      productName: 'Smart Watch',
      description: 'Fitness tracking watch',
      price: 2999,
      categoryId: 1
    };

    const createdProduct: Product = {
      productId: 3,
      ...newProduct,
      categoryName: 'Electronics',
      isActive: true,
      imageUrl: null,
      createdAt: '2026-12-09T12:00:00Z'
    };

    service.createProduct(newProduct).subscribe(product => {
      expect(product).toEqual(createdProduct);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(newProduct);
    request.flush(createdProduct);
  });

  it('should update a product', () => {
    const updatedProduct = {
      productName: 'Updated Headphones',
      description: 'Updated Bluetooth headphones',
      price: 2799,
      categoryId: 1,
      isActive: true
    };

    const response: Product = {
      productId: 1,
      ...updatedProduct,
      categoryName: 'Electronics',
      imageUrl: null,
      createdAt: '2026-12-09T10:00:00Z'
    };

    service.updateProduct(1, updatedProduct).subscribe(product => {
      expect(product).toEqual(response);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updatedProduct);
    request.flush(response);
  });

  it('should delete a product', () => {
    service.deleteProduct(1).subscribe(response => {
      expect(response).toBeNull();
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});

