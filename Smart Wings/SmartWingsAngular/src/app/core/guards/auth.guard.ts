import { inject } from '@angular/core';
import { Router, CanActivateFn } from '@angular/router';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const token = sessionStorage.getItem('token');
  
  if (token) {
    return true;
  } else {
    router.navigate(['/login']);
    return false;
  }
};

export const adminGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const token = sessionStorage.getItem('token');
  const user = sessionStorage.getItem('user');
  
  if (token && user) {
    const userData = JSON.parse(user);
    if (userData.role === 'Admin') {
      return true;
    }
  }
  
  router.navigate(['/login']);
  return false;
};
