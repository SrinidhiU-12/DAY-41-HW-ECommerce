
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Navbar } from './navbar';

describe('Navbar', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Navbar],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the navbar component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the Home navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Home');
  });

  it('should display the Shop navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Shop');
  });

  it('should display the Categories navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Categories');
  });

  it('should display the Cart navigation link', () => {
    expect(fixture.nativeElement.textContent).toContain('Cart');
  });

  it('should display the Admin Panel link', () => {
    expect(fixture.nativeElement.textContent).toContain('Admin Panel');
  });
});
