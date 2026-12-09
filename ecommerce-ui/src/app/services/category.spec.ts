// // import { TestBed } from '@angular/core/testing';
// // import { Category } from './category';

// // describe('Category', () => {
// //   let service: Category;

// //   beforeEach(() => {
// //     TestBed.configureTestingModule({});
// //     service = TestBed.inject(Category);
// //   });

// //   it('should be created', () => {
// //     expect(service).toBeTruthy();
// //   });
// // });


// import { TestBed } from '@angular/core/testing';
// import { provideHttpClient } from '@angular/common/http';
// import { CategoryService } from './category';

// describe('CategoryService', () => {
//   let service: CategoryService;

//   beforeEach(() => {
//     TestBed.configureTestingModule({
//       providers: [provideHttpClient()]
//     });

//     service = TestBed.inject(CategoryService);
//   });

//   it('should be created', () => {
//     expect(service).toBeTruthy();
//   });
// });


import { TestBed } from '@angular/core/testing';
import {
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { CategoryService } from './category';
import { Category } from '../models/category.model';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpMock: HttpTestingController;

  const apiUrl = 'http://localhost:5271/api/categories';

  const mockCategories: Category[] = [
    {
      categoryId: 1,
      categoryName: 'Electronics',
      description: 'Electronic products',
      isActive: true
    },
    {
      categoryId: 2,
      categoryName: 'Fashion',
      description: 'Fashion products',
      isActive: true
    }
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch all categories', () => {
    service.getCategories().subscribe(categories => {
      expect(categories).toEqual(mockCategories);
      expect(categories.length).toBe(2);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategories);
  });

  it('should fetch a category by ID', () => {
    service.getCategoryById(1).subscribe(category => {
      expect(category).toEqual(mockCategories[0]);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('GET');

    request.flush(mockCategories[0]);
  });

  it('should create a category', () => {
    const newCategory = {
      categoryName: 'Books',
      description: 'Books and novels',
      isActive: true
    };

    const createdCategory = {
      ...newCategory,
      categoryId: 3
    };

    service.createCategory(newCategory).subscribe(category => {
      expect(category).toEqual(createdCategory);
    });

    const request = httpMock.expectOne(apiUrl);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(newCategory);

    request.flush(createdCategory);
  });

  it('should update a category', () => {
    const updatedCategory = {
      ...mockCategories[0],
      categoryName: 'Updated Electronics'
    };

    service.updateCategory(1, updatedCategory).subscribe(category => {
      expect(category).toEqual(updatedCategory);
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(updatedCategory);

    request.flush(updatedCategory);
  });

  it('should delete a category', () => {
    service.deleteCategory(1).subscribe(response => {
      expect(response).toBeNull();
    });

    const request = httpMock.expectOne(`${apiUrl}/1`);

    expect(request.request.method).toBe('DELETE');

    request.flush(null);
  });
});


