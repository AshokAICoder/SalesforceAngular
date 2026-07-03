import { Component } from '@angular/core';
import { Contact } from './components/contact/contact';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Contact],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}
