import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EventListenersComponent } from './event-listeners.component';

describe('EventListenersComponent', () => {
  let component: EventListenersComponent;
  let fixture: ComponentFixture<EventListenersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EventListenersComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(EventListenersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
