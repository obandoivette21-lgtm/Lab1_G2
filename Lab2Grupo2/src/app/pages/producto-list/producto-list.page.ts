import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import {
  IonHeader,
  IonToolbar,
  IonTitle,
  IonContent,
  IonList,
  IonItem,
  IonLabel,
  IonButton,
  IonIcon,
  IonFab,
  IonFabButton,
  IonItemSliding,
  IonItemOptions,
  IonItemOption,
  IonNote,
  IonBadge,
  IonRefresher,
  IonRefresherContent,
  IonSpinner,
  IonButtons,
  IonMenuButton
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { add, create, trash, refresh, cubeOutline, alertCircleOutline } from 'ionicons/icons';
import { ProductoService } from '../../services/producto.service';
import { CategoriaService } from '../../services/categoria.service';
import { Producto } from '../../models/Producto';
import { Categoria } from '../../models/Categoria';

@Component({
  selector: 'app-producto-list',
  templateUrl: './producto-list.page.html',
  styleUrls: ['./producto-list.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonContent,
    IonList,
    IonItem,
    IonLabel,
    IonButton,
    IonIcon,
    IonFab,
    IonFabButton,
    IonItemSliding,
    IonItemOptions,
    IonItemOption,
    IonNote,
    IonBadge,
    IonRefresher,
    IonRefresherContent,
    IonSpinner,
    IonButtons,
    IonMenuButton
  ]
})
export class ProductoListPage implements OnInit {
  private productoService = inject(ProductoService);
  private categoriaService = inject(CategoriaService);
  private router = inject(Router);

  productos: Producto[] = [];
  categorias: Categoria[] = [];
  loading = false;

  constructor() {
    addIcons({ add, create, trash, refresh, cubeOutline, alertCircleOutline });
  }

  ngOnInit() {
    this.cargarCategorias();
  }

  ionViewWillEnter() {
    this.cargarProductos();
  }

  cargarCategorias() {
    this.categoriaService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.categorias = res.datos || [];
      }
    });
  }

  cargarProductos(event?: any) {
    this.loading = true;
    this.productoService.listar().subscribe({
      next: (res) => {
        if (res.esCorrecto) {
          this.productos = res.datos || [];
        } else {
          console.error(res.mensaje);
        }
        this.loading = false;
        if (event) {
          event.target.complete();
        }
      },
      error: (err) => {
        console.error(err);
        this.loading = false;
        if (event) {
          event.target.complete();
        }
      }
    });
  }

  getCategoriaDesc(categoriaId?: number): string {
    if (categoriaId === undefined || categoriaId === null) return 'No indicada';
    const cat = this.categorias.find(c => c.categoriaId === categoriaId);
    return cat ? cat.nombreCategoria : `Categoria #${categoriaId}`;
  }

  nuevoProducto() {
    this.router.navigate(['/productos/nuevo']);
  }

  editarProducto(productoId: string) {
    this.router.navigate([`/productos/editar/${productoId}`]);
  }

  eliminarProducto(productoId: string) {
    if (confirm('¿Está seguro de eliminar este producto?')) {
      this.productoService.eliminar(productoId).subscribe((res) => {
        if (res.esCorrecto) {
          this.productos = this.productos.filter(p => p.productoId !== productoId);
        } else {
          alert('No se pudo eliminar el producto: ' + res.mensaje);
        }
      });
    }
  }
}
