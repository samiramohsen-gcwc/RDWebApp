import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssetSourceComponentComponent } from './asset-source.component';

describe('AssetSourceComponentComponent', () => {
  let component: AssetSourceComponentComponent;
  let fixture: ComponentFixture<AssetSourceComponentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AssetSourceComponentComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssetSourceComponentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
