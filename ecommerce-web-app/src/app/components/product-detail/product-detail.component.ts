import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { IProduct } from 'src/app/models/product.model';
import { DataService } from 'src/app/services/data.service';

@Component({
  selector: 'app-product-detail',
  templateUrl: './product-detail.component.html',
  styleUrls: ['./product-detail.component.css']
})
export class ProductDetailComponent {
  product?:IProduct;
  id:any;
  constructor(private dataService:DataService,private activatedRoute:ActivatedRoute){
    this.id=this.activatedRoute.snapshot.paramMap.get('id');
    this.dataService.getProductById(this.id).subscribe((result:IProduct)=>{
      this.product=result;
    })
  }
}
