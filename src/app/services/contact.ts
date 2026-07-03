import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Contact } from '../models/contact';

@Injectable({
  providedIn: 'root'
})
export class ContactService {

  private http = inject(HttpClient);

  apiUrl = 'https://localhost:7053/api/contact';

  saveContact(contact: Contact) {
    return this.http.post(this.apiUrl, contact);
  }
}
