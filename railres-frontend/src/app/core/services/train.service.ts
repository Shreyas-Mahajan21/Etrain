import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { AvailabilityResponse, FareResponse, TrainOutput } from '../models/models';

@Injectable({ providedIn: 'root' })
export class TrainService {
  private base = '/train';

  constructor(private http: HttpClient) {}

  search(source: string, destination: string, date: string) {
    const params = new HttpParams().set('source', source).set('destination', destination).set('date', date);
    return this.http.get<TrainOutput[]>(`${this.base}/search`, { params });
  }

  getById(id: number) {
    return this.http.get<TrainOutput>(`${this.base}/${id}`);
  }

  getAll() {
    return this.http.get<TrainOutput[]>(this.base);
  }

  getFare(trainId: number, fromStation: string, toStation: string, coachType: string) {
    const params = new HttpParams()
      .set('trainId', trainId).set('fromStation', fromStation)
      .set('toStation', toStation).set('coachType', coachType);
    return this.http.get<FareResponse>(`${this.base}/fare`, { params });
  }

  getAvailability(trainId: number, date: string, coachType: string) {
    const params = new HttpParams().set('trainId', trainId).set('date', date).set('coachType', coachType);
    return this.http.get<AvailabilityResponse>('/reservation/availability', { params });
  }

  addTrain(dto: any) { return this.http.post(`${this.base}/add`, dto); }
  addRoutes(trainId: number, routes: any[]) { return this.http.post(`${this.base}/${trainId}/routes`, routes, { responseType: 'text' }); }
  addCoaches(trainId: number, coaches: any[]) { return this.http.post(`${this.base}/${trainId}/coaches`, coaches, { responseType: 'text' }); }
  updateTrain(id: number, dto: any) { return this.http.put(`${this.base}/${id}`, dto, { responseType: 'text' }); }
  updateRoutes(trainId: number, routes: any[]) { return this.http.put(`${this.base}/${trainId}/routes`, routes, { responseType: 'text' }); }
  updateCoaches(trainId: number, coaches: any[]) { return this.http.put(`${this.base}/${trainId}/coaches`, coaches, { responseType: 'text' }); }
  deleteTrain(id: number) { return this.http.delete(`${this.base}/${id}`); }
  getSchedule(date: string, station?: string) {
    let params = new HttpParams().set('date', date);
    if (station) params = params.set('station', station);
    return this.http.get<TrainOutput[]>(`${this.base}/schedule`, { params });
  }
}
