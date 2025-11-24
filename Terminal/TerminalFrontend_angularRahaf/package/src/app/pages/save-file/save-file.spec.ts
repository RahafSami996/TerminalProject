import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SaveFile } from './save-file';

describe('SaveFile', () => {
  let component: SaveFile;
  let fixture: ComponentFixture<SaveFile>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SaveFile]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SaveFile);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
