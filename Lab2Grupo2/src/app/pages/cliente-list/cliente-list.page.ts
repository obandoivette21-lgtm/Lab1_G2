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
import { add, create, trash, refresh, personOutline, alertCircleOutline } from 'ionicons/icons';
import { ClienteService } from '../../services/cliente.service';
import { TipoCedulaService } from '../../services/tipo-cedula.service';
import { Cliente } from '../../models/Cliente';
import { TipoCedula } from '../../models/TipoCedula';

@Component({
  selector: 'app-cliente-list',
  templateUrl: './cliente-list.page.html',
  styleUrls: ['./cliente-list.page.scss'],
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
export class ClienteListPage implements OnInit {
  private clienteService = inject(ClienteService);
  private tipoCedulaService = inject(TipoCedulaService);
  private router = inject(Router);

  clientes: Cliente[] = [];
  tiposCedula: TipoCedula[] = [];
  loading = false;

  constructor() {
    addIcons({ add, create, trash, refresh, personOutline, alertCircleOutline });
  }

  ngOnInit() {
    this.cargarTiposCedula();
  }

  ionViewWillEnter() {
    this.cargarClientes();
  }

  cargarTiposCedula() {
    this.tipoCedulaService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.tiposCedula = res.datos || [];
      }
    });
  }

  cargarClientes(event?: any) {
    this.loading = true;
    this.clienteService.listar().subscribe({
      next: (res) => {
        if (res.esCorrecto) {
          this.clientes = res.datos || [];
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

  getTipoCedulaDesc(tipoCedulaId?: number): string {
    if (tipoCedulaId === undefined || tipoCedulaId === null) return 'No indicado';
    const tipo = this.tiposCedula.find(t => t.tipoCedula1 === tipoCedulaId);
    return tipo ? tipo.descripcion : `Tipo #${tipoCedulaId}`;
  }

  nuevoCliente() {
    this.router.navigate(['/clientes/nuevo']);
  }

  editarCliente(clienteId: number) {
    this.router.navigate([`/clientes/editar/${clienteId}`]);
  }

  eliminarCliente(clienteId: number) {
    if (confirm('¿Está seguro de eliminar este cliente?')) {
      this.clienteService.eliminar(clienteId).subscribe((res) => {
        if (res.esCorrecto) {
          this.clientes = this.clientes.filter(c => c.clienteId !== clienteId);
        } else {
          alert('No se pudo eliminar el cliente: ' + res.mensaje);
        }
      });
    }
  }
}
