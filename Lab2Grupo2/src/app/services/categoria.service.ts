import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of } from 'rxjs';
import { Categoria } from '../models/Categoria';
import { Respuesta } from '../interfaces/Respuesta';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root',
})
export class CategoriaService {
  private http = inject(HttpClient);

  listar(): Observable<Respuesta<Categoria[]>> {
    return this.http.get<Respuesta<Categoria[]>>(`${baseUrl}/Categoria`).pipe(
      catchError((error) => {
        console.error('Error al listar categorías:', error);
        return of({ esCorrecto: false, mensaje: 'Error al obtener la lista de categorías.', datos: [] } as Respuesta<Categoria[]>);
      })
    );
  }
}
