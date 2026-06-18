import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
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
  IonGrid,
  IonRow,
  IonCol,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonText,
  IonList,
  IonSpinner
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { save, trash, add, arrowBack, addCircleOutline, trashOutline } from 'ionicons/icons';
import { PedidoService } from '../../services/pedido.service';
import { ClienteService } from '../../services/cliente.service';
import { ProductoService } from '../../services/producto.service';
import { Cliente } from '../../models/Cliente';
import { Producto } from '../../models/Producto';
import { Pedido } from '../../models/Pedido';

@Component({
  selector: 'app-pedido-form',
  templateUrl: './pedido-form.page.html',
  styleUrls: ['./pedido-form.page.scss'],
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
    IonGrid,
    IonRow,
    IonCol,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonText,
    IonList,
    IonSpinner
  ]
})
export class PedidoFormPage implements OnInit {
  private fb = inject(FormBuilder);
  private pedidoService = inject(PedidoService);
  private clienteService = inject(ClienteService);
  private productoService = inject(ProductoService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  pedidoForm: FormGroup;
  clientes: Cliente[] = [];
  productos: Producto[] = [];
  pedidoId: number | null = null;
  isEditMode = false;
  loading = false;

  constructor() {
    addIcons({ save, trash, add, arrowBack, addCircleOutline, trashOutline });
    this.initForm();
  }

  ngOnInit() {
    this.cargarClientes();
    this.cargarProductos();
    
    // Check if we are in edit mode
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.pedidoId = +idParam;
      this.isEditMode = true;
      this.cargarPedido(this.pedidoId);
    }
  }

  initForm() {
    this.pedidoForm = this.fb.group({
      clienteId: [null, [Validators.required]],
      fechaPedido: [new Date().toISOString().substring(0, 16), [Validators.required]], // ISO format local friendly
      moneda: ['CRC', [Validators.required]],
      total: [0],
      detallesPedidos: this.fb.array([])
    });

    // Listen to changes to calculate total automatically
    this.pedidoForm.get('detallesPedidos')?.valueChanges.subscribe(() => {
      this.calcularTotal();
    });
  }

  get detalles(): FormArray {
    return this.pedidoForm.get('detallesPedidos') as FormArray;
  }

  cargarClientes() {
    this.clienteService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.clientes = res.datos || [];
      }
    });
  }

  cargarProductos() {
    this.productoService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.productos = res.datos || [];
      }
    });
  }

  cargarPedido(id: number) {
    this.loading = true;
    this.pedidoService.buscar(id).subscribe((res) => {
      this.loading = false;
      if (res.esCorrecto && res.datos) {
        const pedido = res.datos;
        
        // Format date to yyyy-MM-ddTHH:mm for datetime-local input
        const fechaFormatted = new Date(pedido.fechaPedido).toISOString().substring(0, 16);

        this.pedidoForm.patchValue({
          clienteId: pedido.clienteId,
          fechaPedido: fechaFormatted,
          moneda: pedido.moneda,
          total: pedido.total
        });

        // Populate details FormArray
        this.detalles.clear();
        if (pedido.detallesPedidos && pedido.detallesPedidos.length > 0) {
          pedido.detallesPedidos.forEach(det => {
            this.detalles.push(this.fb.group({
              detalleId: [det.detalleId || 0],
              pedidoId: [det.pedidoId || id],
              productoId: [det.productoId, [Validators.required]],
              cantidad: [det.cantidad, [Validators.required, Validators.min(1)]],
              precioUnitario: [det.precioUnitario, [Validators.required, Validators.min(0)]],
              descuento: [det.descuento || 0, [Validators.required, Validators.min(0)]]
            }));
          });
        }
      } else {
        alert('No se pudo cargar el pedido.');
        this.router.navigate(['/pedidos']);
      }
    });
  }

  agregarDetalle() {
    const detalleGroup = this.fb.group({
      detalleId: [0],
      pedidoId: [this.pedidoId || 0],
      productoId: [null, [Validators.required]],
      cantidad: [1, [Validators.required, Validators.min(1)]],
      precioUnitario: [0, [Validators.required, Validators.min(0)]],
      descuento: [0, [Validators.required, Validators.min(0)]]
    });

    this.detalles.push(detalleGroup);
  }

  eliminarDetalle(index: number) {
    this.detalles.removeAt(index);
  }

  onProductoChange(index: number) {
    const detalle = this.detalles.at(index);
    const prodId = detalle.get('productoId')?.value;
    const producto = this.productos.find(p => p.productoId === prodId);
    if (producto) {
      detalle.patchValue({
        precioUnitario: producto.precio
      });
    }
  }

  calcularTotal() {
    let sum = 0;
    this.detalles.controls.forEach(control => {
      const cantidad = control.get('cantidad')?.value || 0;
      const precioUnitario = control.get('precioUnitario')?.value || 0;
      const descuento = control.get('descuento')?.value || 0;
      sum += (cantidad * precioUnitario) - descuento;
    });
    this.pedidoForm.get('total')?.setValue(sum, { emitEvent: false });
  }

  guardar() {
    if (this.pedidoForm.invalid) {
      this.pedidoForm.markAllAsTouched();
      alert('Por favor complete los campos obligatorios.');
      return;
    }

    if (this.detalles.length === 0) {
      alert('Debe agregar al menos un detalle al pedido.');
      return;
    }

    this.loading = true;
    const formValue = this.pedidoForm.value;
    
    const pedidoPayload: Pedido = {
      pedidoId: this.pedidoId || 0,
      clienteId: formValue.clienteId,
      fechaPedido: new Date(formValue.fechaPedido).toISOString(),
      moneda: formValue.moneda,
      total: formValue.total,
      detallesPedidos: formValue.detallesPedidos
    };

    if (this.isEditMode) {
      this.pedidoService.modificar(pedidoPayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/pedidos']);
        } else {
          alert('Error al actualizar el pedido: ' + res.mensaje);
        }
      });
    } else {
      this.pedidoService.insertar(pedidoPayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/pedidos']);
        } else {
          alert('Error al guardar el pedido: ' + res.mensaje);
        }
      });
    }
  }

  cancelar() {
    this.router.navigate(['/pedidos']);
  }
}
