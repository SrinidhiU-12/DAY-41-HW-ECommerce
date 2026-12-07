
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Navbar } from './navbar';

describe('Navbar', () => {
  let component: Navbar;
  let fixture: ComponentFixture<Navbar>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Navbar]
    }).compileComponents();

    fixture = TestBed.createComponent(Navbar);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the navbar component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the Home navigation link', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Home');
  });

  it('should display the Shop navigation link', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Shop');
  });

  it('should display the Categories navigation link', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Categories');
  });

  it('should display the Cart navigation link', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Cart');
  });
});
