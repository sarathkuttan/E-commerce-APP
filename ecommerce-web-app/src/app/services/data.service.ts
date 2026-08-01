import { Injectable } from '@angular/core';
import {HttpClient} from '@angular/common/http'
import { Observable } from 'rxjs';
import { ICategory } from '../models/category.model';
import { IProduct } from '../models/product.model';
@Injectable({
  providedIn: 'root'
})
export class DataService {
private baseUrl='https://api.escuelajs.co/api/v1'
private my_api_url='http://localhost:5186/api'
private my_pro_url='http://localhost:5186/api'
  constructor(private http:HttpClient) { }
  getCategories():Observable<ICategory[]>{
    return this.http.get<ICategory[]>(`${this.my_api_url}/Category`)
  }
  getProducts():Observable<IProduct[]>{
    return this.http.get<IProduct[]>(`${this.my_pro_url}/Product`)
  }
  //get single product detail
  getProductById(id:number):Observable<IProduct>{
      return this.http.get<IProduct>(`${this.my_pro_url}/Product/${id}`)
  }
  GetProductByCatId(id:number):Observable<IProduct[]>{
    return this.http.get<IProduct[]>(`${this.my_api_url}/Product/category/${id}`)
  }
}
