import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
import { Pedido } from '../models/Pedido';
import { Respuesta } from '../interfaces/Respuesta';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root',
})
export class PedidoService {
  private http = inject(HttpClient);

  listar(): Observable<Respuesta<Pedido[]>> {
    return this.http.get<Respuesta<Pedido[]>>(`${baseUrl}/Pedido`).pipe(
      catchError((error) => {
        console.error('Error al listar pedidos:', error);
        return of({ esCorrecto: false, mensaje: 'Error al obtener la lista de pedidos.', datos: [] } as Respuesta<Pedido[]>);
      })
    );
  }

  buscar(id: number): Observable<Respuesta<Pedido>> {
    return this.http.get<Respuesta<Pedido>>(`${baseUrl}/Pedido/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al buscar pedido ${id}:`, error);
        return of({ esCorrecto: false, mensaje: `Error al obtener el pedido con id ${id}.`, datos: null as any } as Respuesta<Pedido>);
      })
    );
  }

  insertar(pedido: Pedido): Observable<Respuesta<Pedido>> {
    return this.http.post<Respuesta<Pedido>>(`${baseUrl}/Pedido`, pedido).pipe(
      catchError((error) => {
        console.error('Error al insertar pedido:', error);
        return of({ esCorrecto: false, mensaje: 'Error al guardar el pedido.', datos: null as any } as Respuesta<Pedido>);
      })
    );
  }

  modificar(pedido: Pedido): Observable<Respuesta<Pedido>> {
    return this.http.put<Respuesta<Pedido>>(`${baseUrl}/Pedido`, pedido).pipe(
      catchError((error) => {
        console.error('Error al modificar pedido:', error);
        return of({ esCorrecto: false, mensaje: 'Error al actualizar el pedido.', datos: null as any } as Respuesta<Pedido>);
      })
    );
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${baseUrl}/Pedido/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al eliminar pedido ${id}:`, error);
        return of({ esCorrecto: false, mensaje: 'Error al eliminar el pedido.', datos: false } as Respuesta<boolean>);
      })
    );
  }
}
