import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Contact as ContactModel } from '../../models/contact';
import { ContactService } from '../../services/contact';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.css'
})
export class Contact {

  constructor(private service: ContactService) { }

  contact: ContactModel = {
    firstName: '',
    lastName: '',
    email: '',
    phone: ''
  };

  saveContact() {
    this.service.saveContact(this.contact)
      .subscribe({
        next: () => {
            alert("Contact Saved Successfully");

            // Clear the form
            this.contact = {
                firstName: '',
                lastName: '',
                email: '',
                phone: ''
            };
        },
        error: (err) => {
            console.log(err);
        }
    });
}

}
