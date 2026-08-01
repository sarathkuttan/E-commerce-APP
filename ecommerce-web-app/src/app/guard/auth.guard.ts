import { Injectable, inject } from '@angular/core';
import { CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route, state) => {
  return inject(AuthService).isLoggedIn();
};
//old method
// @Injectable({
//   providedIn:'root',
// })
// export class authGuard implements CanActivate{
//   constructor(private authSer:AuthService,private router:Router){}
 
// canActivate():boolean{
// if(this.authSer.getToken()){
//   return true;
// }
// else{
//   this.router.navigateByUrl('login');
//   return false;
// }

