import { Component } from '@angular/core';
import{FormGroup,FormControl,Validators,FormBuilder} from '@angular/forms'
import { Router } from '@angular/router';
import { AuthService } from 'src/app/services/auth.service';
@Component({
  selector: 'app-login-page',
  templateUrl: './login-page.component.html',
  styleUrls: ['./login-page.component.css']
})
export class LoginPageComponent {
  responseText=''
  alertClass=''
  constructor(private formBuild:FormBuilder,private authService:AuthService,private router:Router){

  }
  loginform=this.formBuild.group({
    email:[null,[Validators.required,Validators.email]],
    password:[null,[Validators.required,Validators.minLength(6)]]
  })
// loginform=new FormGroup({
//   email:new FormControl(''),
//   password:new FormControl('')
// })
get email(){
  return this.loginform.get('email')
}
get password(){
  return this.loginform.get('password')
}
onSubmitHandler(){
  //console.log(this.loginform.value)
  this.authService.login(this.loginform.value).subscribe((response:any)=>{
    console.log(response)
    this.responseText='Login success!'
    this.alertClass='alert alert-success'
    localStorage.setItem('token',response.access_token)//store token
    this.router.navigateByUrl('')
  },(error:any)=>{
    console.log(error)
    this.responseText='Oops! something went wrong,please try again!'
    this.alertClass='alert alert-danger'
  })
}
}
