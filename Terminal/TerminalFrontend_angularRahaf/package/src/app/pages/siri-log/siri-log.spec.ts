import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SiriLog } from './siri-log';

describe('SiriLog', () => {
  let component: SiriLog;
  let fixture: ComponentFixture<SiriLog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SiriLog]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SiriLog);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
