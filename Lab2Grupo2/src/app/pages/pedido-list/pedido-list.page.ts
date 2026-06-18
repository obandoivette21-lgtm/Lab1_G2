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
  IonGrid,
  IonRow,
  IonCol,
  IonCard,
  IonCardHeader,
  IonCardTitle,
  IonCardContent,
  IonButtons,
  IonSpinner,
  IonMenuButton
} from '@ionic/angular/standalone';
import { addIcons } from 'ionicons';
import { add, create, trash, refresh, cartOutline, documentTextOutline, alertCircleOutline } from 'ionicons/icons';
import { PedidoService } from '../../services/pedido.service';
import { ClienteService } from '../../services/cliente.service';
import { Pedido } from '../../models/Pedido';
import { Cliente } from '../../models/Cliente';

@Component({
  selector: 'app-pedido-list',
  templateUrl: './pedido-list.page.html',
  styleUrls: ['./pedido-list.page.scss'],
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
    IonGrid,
    IonRow,
    IonCol,
    IonCard,
    IonCardHeader,
    IonCardTitle,
    IonCardContent,
    IonButtons,
    IonSpinner,
    IonMenuButton
  ]
})
export class PedidoListPage implements OnInit {
  private pedidoService = inject(PedidoService);
  private clienteService = inject(ClienteService);
  private router = inject(Router);

  pedidos: Pedido[] = [];
  clientes: Cliente[] = [];
  loading = false;

  constructor() {
    addIcons({ add, create, trash, refresh, cartOutline, documentTextOutline, alertCircleOutline });
  }

  ngOnInit() {
    this.cargarClientes();
  }

  ionViewWillEnter() {
    this.cargarPedidos();
  }

  cargarClientes() {
    this.clienteService.listar().subscribe((res) => {
      if (res.esCorrecto) {
        this.clientes = res.datos || [];
      }
      // Load orders after loading clients to match names
      this.cargarPedidos();
    });
  }

  cargarPedidos(event?: any) {
    this.loading = true;
    this.pedidoService.listar().subscribe({
      next: (res) => {
        if (res.esCorrecto) {
          this.pedidos = res.datos || [];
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

  getNombreCliente(clienteId: number): string {
    const cliente = this.clientes.find(c => c.clienteId === clienteId);
    return cliente ? cliente.nombre : `Cliente #${clienteId}`;
  }

  nuevoPedido() {
    this.router.navigate(['/pedidos/nuevo']);
  }

  editarPedido(pedidoId: number) {
    this.router.navigate([`/pedidos/editar/${pedidoId}`]);
  }

  eliminarPedido(pedidoId: number) {
    if (confirm('¿Está seguro de eliminar este pedido?')) {
      this.pedidoService.eliminar(pedidoId).subscribe((res) => {
        if (res.esCorrecto) {
          this.pedidos = this.pedidos.filter(p => p.pedidoId !== pedidoId);
        } else {
          alert('No se pudo eliminar el pedido: ' + res.mensaje);
        }
      });
    }
  }
}
