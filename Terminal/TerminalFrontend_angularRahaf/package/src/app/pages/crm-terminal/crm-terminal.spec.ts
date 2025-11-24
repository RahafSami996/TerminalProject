import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CrmTerminal } from './crm-terminal';

describe('CrmTerminal', () => {
  let component: CrmTerminal;
  let fixture: ComponentFixture<CrmTerminal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CrmTerminal]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CrmTerminal);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
