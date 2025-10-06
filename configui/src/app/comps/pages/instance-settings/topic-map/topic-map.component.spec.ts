import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TopicMapComponent } from './topic-map.component';

describe('TopicMapComponent', () => {
  let component: TopicMapComponent;
  let fixture: ComponentFixture<TopicMapComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TopicMapComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TopicMapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
