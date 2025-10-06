import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateListenerComponent } from './create-listener.component';

describe('CreateListenerComponent', () => {
  let component: CreateListenerComponent;
  let fixture: ComponentFixture<CreateListenerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateListenerComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CreateListenerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
