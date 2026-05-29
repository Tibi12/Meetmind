import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MeetingCreatePageComponent } from './meeting-create-page';

describe('MeetingCreatePage', () => {
  let component: MeetingCreatePageComponent;
  let fixture: ComponentFixture<MeetingCreatePageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MeetingCreatePageComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MeetingCreatePageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
