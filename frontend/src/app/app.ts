import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { Login } from './auth/login';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, Login],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {}
