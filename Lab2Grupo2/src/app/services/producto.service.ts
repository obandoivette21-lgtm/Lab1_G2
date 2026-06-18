import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of } from 'rxjs';
import { Producto } from '../models/Producto';
import { Respuesta } from '../interfaces/Respuesta';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root',
})
export class ProductoService {
  private http = inject(HttpClient);

  listar(): Observable<Respuesta<Producto[]>> {
    return this.http.get<Respuesta<Producto[]>>(`${baseUrl}/Producto`).pipe(
      catchError((error) => {
        console.error('Error al listar productos:', error);
        return of({ esCorrecto: false, mensaje: 'Error al obtener la lista de productos.', datos: [] } as Respuesta<Producto[]>);
      })
    );
  }

  buscar(id: string): Observable<Respuesta<Producto>> {
    return this.http.get<Respuesta<Producto>>(`${baseUrl}/Producto/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al buscar producto ${id}:`, error);
        return of({ esCorrecto: false, mensaje: `Error al obtener el producto con id ${id}.`, datos: null as any } as Respuesta<Producto>);
      })
    );
  }

  insertar(producto: Producto): Observable<Respuesta<Producto>> {
    return this.http.post<Respuesta<Producto>>(`${baseUrl}/Producto`, producto).pipe(
      catchError((error) => {
        console.error('Error al insertar producto:', error);
        return of({ esCorrecto: false, mensaje: 'Error al guardar el producto.', datos: null as any } as Respuesta<Producto>);
      })
    );
  }

  modificar(producto: Producto): Observable<Respuesta<Producto>> {
    return this.http.put<Respuesta<Producto>>(`${baseUrl}/Producto`, producto).pipe(
      catchError((error) => {
        console.error('Error al modificar producto:', error);
        return of({ esCorrecto: false, mensaje: 'Error al actualizar el producto.', datos: null as any } as Respuesta<Producto>);
      })
    );
  }

  eliminar(id: string): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${baseUrl}/Producto/${id}`).pipe(
      catchError((error) => {
        console.error(`Error al eliminar producto ${id}:`, error);
        return of({ esCorrecto: false, mensaje: 'Error al eliminar el producto.', datos: false } as Respuesta<boolean>);
      })
    );
  }
}
