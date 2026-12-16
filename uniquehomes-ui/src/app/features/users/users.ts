import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { UserService } from '../../core/services/users/users.service';
import { User } from '../../core/models/user.model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpHeaders } from '@angular/common/http';

@Component({
  selector: 'app-user',
  templateUrl: './users.html',
  imports: [
    CommonModule,
    FormsModule
  ]
})
export class UserComponent implements OnInit {

  users: User[] = [];

  user: User = {
    userId: 0,
    userName: '',
    password: '',
    roleId: 0,
    email: '',
    countryCode: 0,
    mobileNo: '',
    createdBy:0 ,
    createdOn:new Date() ,
    updatedBy:0 ,
    updatedOn: new Date()
  };

  isEdit = false;

  constructor(private userService: UserService, private cdr: ChangeDetectorRef) { }


  ngOnInit() {    
    this.loadUsers();
  }

  loadUsers() {
    this.userService.getUsers().subscribe(data => {
      this.users = data;
      this.cdr.detectChanges();      
    });
  }

  saveUser() {

    if (this.isEdit) {

      this.userService.updateUser(
        this.user.userId!,
        this.user
      ).subscribe(() => {

        this.resetForm();
        this.loadUsers();
      });

    } else {

      this.userService.addUser(
        this.user
      ).subscribe(() => {

        this.resetForm();
        this.loadUsers();
      });
    }
  }

  editUser(user: User) {
    this.user = { ...user };
    this.isEdit = true;
  }

  deleteUser(id: number) {

    if (confirm('Delete User?')) {

      this.userService.deleteUser(id)
        .subscribe(() => {
          this.loadUsers();
        });
    }
  }

  resetForm() {
    this.user = {
      userId: 0,
      userName: '',
      password: '',
      roleId: 0,
      email: '',
      countryCode: 0,
      mobileNo: '',
      createdBy: 0,
      createdOn: new Date(),
      updatedBy: 0,
      updatedOn: new Date()
    };
    this.isEdit = false;
  }
}
