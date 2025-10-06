import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddNewQueryComponent } from './add-new-query.component';

describe('AddNewQueryComponent', () => {
  let component: AddNewQueryComponent;
  let fixture: ComponentFixture<AddNewQueryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddNewQueryComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AddNewQueryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
