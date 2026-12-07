
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Footer } from './footer';

describe('Footer', () => {
  let component: Footer;
  let fixture: ComponentFixture<Footer>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Footer],
      providers: [provideRouter([])]
    }).compileComponents();

    fixture = TestBed.createComponent(Footer);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the footer component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the NexaMart brand name', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.querySelector('.brand-name')?.textContent)
      .toContain('Nexa');
    expect(element.querySelector('.brand-name')?.textContent)
      .toContain('Mart');
  });

  it('should display the footer navigation sections', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('Explore');
    expect(element.textContent).toContain('Customer Care');
    expect(element.textContent).toContain('Stay Connected');
  });

  it('should display the current year', () => {
    expect(component.currentYear).toBe(new Date().getFullYear());
  });

  it('should display the copyright information', () => {
    const element: HTMLElement = fixture.nativeElement;

    expect(element.textContent).toContain('All rights reserved.');
  });
});
