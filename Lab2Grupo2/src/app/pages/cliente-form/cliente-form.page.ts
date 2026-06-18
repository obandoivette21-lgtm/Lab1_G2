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
import { ClienteService } from '../../services/cliente.service';
import { TipoCedulaService } from '../../services/tipo-cedula.service';
import { TipoCedula } from '../../models/TipoCedula';
import { Cliente } from '../../models/Cliente';

@Component({
  selector: 'app-cliente-form',
  templateUrl: './cliente-form.page.html',
  styleUrls: ['./cliente-form.page.scss'],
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
export class ClienteFormPage implements OnInit {
  private fb = inject(FormBuilder);
  private clienteService = inject(ClienteService);
  private tipoCedulaService = inject(TipoCedulaService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  clienteForm: FormGroup;
  tiposCedula: TipoCedula[] = [];
  clienteId: number | null = null;
  isEditMode = false;
  loading = false;

  constructor() {
    addIcons({ save, arrowBack });
    this.initForm();
  }

  ngOnInit() {
    this.cargarTiposCedula();

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.clienteId = +idParam;
      this.isEditMode = true;
      this.cargarCliente(this.clienteId);
    }
  }

  initForm() {
    this.clienteForm = this.fb.group({
      nombre: ['', [Validators.required]],
      tipoCedula: [null, [Validators.required]],
      email: ['', [Validators.email]],
      telefono: [''],
      activo: [true]
    });
  }

  cargarTiposCedula() {
    this.tipoCedulaService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.tiposCedula = res.datos || [];
      }
    });
  }

  cargarCliente(id: number) {
    this.loading = true;
    this.clienteService.buscar(id).subscribe((res) => {
      this.loading = false;
      if (res.esCorrecto && res.datos) {
        const cliente = res.datos;
        this.clienteForm.patchValue({
          nombre: cliente.nombre,
          tipoCedula: cliente.tipoCedula,
          email: cliente.email || '',
          telefono: cliente.telefono || '',
          activo: cliente.activo ?? true
        });
      } else {
        alert('No se pudo cargar el cliente.');
        this.router.navigate(['/clientes']);
      }
    });
  }

  guardar() {
    if (this.clienteForm.invalid) {
      this.clienteForm.markAllAsTouched();
      alert('Por favor complete los campos obligatorios.');
      return;
    }

    this.loading = true;
    const formValue = this.clienteForm.value;

    const clientePayload: Cliente = {
      clienteId: this.clienteId || 0,
      nombre: formValue.nombre,
      tipoCedula: formValue.tipoCedula,
      email: formValue.email || undefined,
      telefono: formValue.telefono || undefined,
      activo: formValue.activo
    };

    if (this.isEditMode) {
      this.clienteService.modificar(clientePayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/clientes']);
        } else {
          alert('Error al actualizar el cliente: ' + res.mensaje);
        }
      });
    } else {
      this.clienteService.insertar(clientePayload).subscribe((res) => {
        this.loading = false;
        if (res.esCorrecto) {
          this.router.navigate(['/clientes']);
        } else {
          alert('Error al guardar el cliente: ' + res.mensaje);
        }
      });
    }
  }

  cancelar() {
    this.router.navigate(['/clientes']);
  }
}
