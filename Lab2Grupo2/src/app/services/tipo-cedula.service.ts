import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, of } from 'rxjs';
import { TipoCedula } from '../models/TipoCedula';
import { Respuesta } from '../interfaces/Respuesta';

const baseUrl = environment.baseUrl;

@Injectable({
  providedIn: 'root',
})
export class TipoCedulaService {
  private http = inject(HttpClient);

  listar(): Observable<Respuesta<TipoCedula[]>> {
    return this.http.get<Respuesta<TipoCedula[]>>(`${baseUrl}/TipoCedula`).pipe(
      catchError((error) => {
        console.error('Error al listar tipos de cédula:', error);
        return of({ esCorrecto: false, mensaje: 'Error al obtener la lista de tipos de cédula.', datos: [] } as Respuesta<TipoCedula[]>);
      })
    );
  }
}
