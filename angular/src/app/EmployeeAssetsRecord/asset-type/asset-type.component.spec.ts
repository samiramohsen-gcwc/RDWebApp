import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssetTypeComponentComponent } from './asset-type.component';

describe('AssetTypeComponentComponent', () => {
  let component: AssetTypeComponentComponent;
  let fixture: ComponentFixture<AssetTypeComponentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AssetTypeComponentComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssetTypeComponentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
