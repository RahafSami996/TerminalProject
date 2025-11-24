import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';
import { provideAnimations } from '@angular/platform-browser/animations';
import { importProvidersFrom } from '@angular/core';
import { ToastrModule } from 'ngx-toastr';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

bootstrapApplication(AppComponent, {
  ...appConfig, // نفرد كل شيء أولاً
  providers: [
    ...(appConfig.providers ?? []), // ندمج مزودات appConfig
    provideAnimations(),
    importProvidersFrom(MatProgressSpinnerModule),
    importProvidersFrom(
      ToastrModule.forRoot({
        timeOut: 3000,
        closeButton: true,
        progressBar: true,
        positionClass: 'toast-bottom-right'
      })
    )
  ]
})
.catch(err => console.error(err));
