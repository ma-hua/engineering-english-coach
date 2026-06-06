import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { MatSnackBar } from '@angular/material/snack-bar';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError(error => {
      let message = 'An unexpected error occurred.';

      if (error.status === 0) {
        message = 'Cannot connect to the server. Please check if the backend is running.';
      } else if (error.error?.detail) {
        message = error.error.detail;
      } else if (error.error?.title) {
        message = error.error.title;
      } else if (error.message) {
        message = error.message;
      }

      snackBar.open(message, 'Dismiss', {
        duration: 5000,
        panelClass: ['error-snackbar']
      });

      return throwError(() => error);
    })
  );
};
