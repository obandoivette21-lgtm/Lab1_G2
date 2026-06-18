import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {
  IonHeader,
  IonToolbar,
  IonTitle,
  IonContent,
  IonItem,
  IonLabel,
  IonButton,
  IonIcon,
  IonInput,
  IonSelect,
  IonSelectOption,
  IonButtons,
  IonBackButton,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonText,
  IonSpinner,
  IonCheckbox
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { save, arrowBack } from 'ionicons/icons';
import { ProductoService } from '../../services/producto.service';
import { CategoriaService } from '../../services/categoria.service';
import { Categoria } from '../../models/Categoria';
import { Producto } from '../../models/Producto';

@Component({
  selector: 'app-producto-form',
  templateUrl: './producto-form.page.html',
  styleUrls: ['./producto-form.page.scss'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    IonHeader,
    IonToolbar,
    IonTitle,
    IonContent,
    IonItem,
    IonLabel,
    IonButton,
    IonIcon,
    IonInput,
    IonSelect,
    IonSelectOption,
    IonButtons,
    IonBackButton,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonText,
    IonSpinner,
    IonCheckbox
  ]
})
export class ProductoFormPage implements OnInit {
  private fb = inject(FormBuilder);
  private productoService = inject(ProductoService);
  private categoriaService = inject(CategoriaService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  productoForm: FormGroup;
  categorias: Categoria[] = [];
  productoId: string | null = null;
  isEditMode = false;
  loading = false;

  constructor() {
    addIcons({ save, arrowBack });
    this.initForm();
  }

  ngOnInit() {
    this.cargarCategorias();

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.productoId = idParam;
      this.isEditMode = true;
      this.cargarProducto(this.productoId);
    }
  }

  initForm() {
    this.productoForm = this.fb.group({
      productoId: ['', [Validators.required]],
      nombre: ['', [Validators.required]],
      categoriaId: [null, [Validators.required]],
      precio: [0, [Validators.required, Validators.min(0)]],
      stock: [0, [Validators.required, Validators.min(0)]],
      activo: [true]
    });
  }

  cargarCategorias() {
    this.categoriaService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.categorias = res.datos || [];
      }
    });
  }

  cargarProducto(id: string) {
    this.loading = true;
    this.productoService.buscar(id).subscribe((res) => {
      this.loading = false;
      if (res.esCorrecto && res.datos) {
        const producto = res.datos;
        this.productoForm.patchValue({
          productoId: producto.productoId,
          nombre: producto.nombre,
          categoriaId: producto.categoriaId,
          precio: producto.precio,
          stock: producto.stock,
          activo: producto.activo ?? true
        });
      } else {
        alert('No se pudo cargar el producto.');
        this.router.navigate(['/productos']);
      }
    });
  }

  guardar() {
    if (this.productoForm.invalid) {
      this.productoForm.markAllAsTouched();
      alert('Por favor complete los campos obligatorios.');
      return;
    }

    this.loading = true;
    const formValue = this.productoForm.value;

    const productoPayload: Producto = {
      productoId: formValue.productoId,
      nombre: formValue.nombre,
      categoriaId: formValue.categoriaId,
      precio: formValue.precio,
      stock: formValue.stock,
      activo: formValue.activo
    };

    if (this.isEditMode) {
      this.productoService.modificar(productoPayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/productos']);
        } else {
          alert('Error al actualizar el producto: ' + res.mensaje);
        }
      });
    } else {
      this.productoService.insertar(productoPayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/productos']);
        } else {
          alert('Error al guardar el producto: ' + res.mensaje);
        }
      });
    }
  }

  cancelar() {
    this.router.navigate(['/productos']);
  }
}
