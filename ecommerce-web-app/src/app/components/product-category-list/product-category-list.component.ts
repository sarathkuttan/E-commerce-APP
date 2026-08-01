import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { IProduct } from 'src/app/models/product.model';
import { DataService } from 'src/app/services/data.service';

@Component({
  selector: 'app-product-category-list',
  templateUrl: './product-category-list.component.html',
  styleUrls: ['./product-category-list.component.css']
})
export class ProductCategoryListComponent {
  product? :IProduct[];
  id:any;
  constructor(private dataService:DataService,private activatedRouter:ActivatedRoute,private router :Router)
  {
    this.id = this.activatedRouter.snapshot.paramMap.get('id');
    this.dataService.GetProductByCatId(this.id).subscribe((response :IProduct[])=>{
      this.product=response
    })
  }
  onButtonClick(product: IProduct) {
    this.router.navigate(['product-detail',product.productId])
    }

}
