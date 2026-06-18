import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, map, Observable, of } from 'rxjs';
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
}
