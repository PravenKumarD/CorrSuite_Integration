import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EditListenerComponent } from './edit-listener.component';

describe('EditListenerComponent', () => {
  let component: EditListenerComponent;
  let fixture: ComponentFixture<EditListenerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EditListenerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(EditListenerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
