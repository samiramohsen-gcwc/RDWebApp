import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';


@NgModule({
  imports: [
    RouterModule.forChild([
      {
        path: '',
        children: [
          { path: '', redirectTo: 'notifications' },
          { path: '**', redirectTo: 'notifications' }
        ]
      },
    ],
    )
  ],
  exports: [RouterModule]
})
export class templateRoutingModule {
}
