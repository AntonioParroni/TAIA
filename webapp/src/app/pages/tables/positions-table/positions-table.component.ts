import { Component, OnInit } from '@angular/core';
import { LocalDataSource } from 'ng2-smart-table';
import { PositionService } from '../../../@core/services/position.service';

@Component({
  selector: 'ngx-positions-table',
  templateUrl: './positions-table.component.html',
  styleUrls: ['./positions-table.component.scss'],
})
export class PositionsTableComponent implements OnInit {

  constructor(private positionService: PositionService) { }

  settings = {
    add: {
      addButtonContent: '<i class="nb-plus"></i>',
      createButtonContent: '<i class="nb-checkmark"></i>',
      cancelButtonContent: '<i class="nb-close"></i>',
      confirmCreate: true,
    },
    edit: {
      editButtonContent: '<i class="nb-edit"></i>',
      saveButtonContent: '<i class="nb-checkmark"></i>',
      cancelButtonContent: '<i class="nb-close"></i>',
      confirmSave: true,
    },
    delete: {
      deleteButtonContent: '<i class="nb-trash"></i>',
      confirmDelete: true,
    },
    columns: {
      id: {
        title: 'id',
        editable: false,
        addable: false,
        hide: true,
      },
      positionName: {
        title: 'Position name',
        sort: true,
        sortDirection: 'asc',
      },
    },
  };

  source: LocalDataSource = new LocalDataSource();

  ngOnInit(): void {
    this.refreshTable(this.source);
  }

  private refreshTable(source: LocalDataSource) {
    this.positionService.getAllPositions().subscribe((data) =>  source.load(data) );
  }

  onDeleteConfirm($event): void { // HTTP DELETE
    if (window.confirm('Are you sure you want to delete?')) {
      this.positionService.removeById($event.data.id).subscribe(() => {
        this.refreshTable(this.source);
      });
      $event.confirm.resolve();
    } else {
      $event.confirm.reject();
    }
  }

  onCreateConfirm($event): void { // HTTP POST
    this.positionService.add($event.newData).subscribe(
      complete => {
        this.refreshTable(this.source);
        $event.confirm.resolve();
      },
    );
  }

  onSaveConfirm($event: any): void { // HTTP PUT
    this.positionService.update($event.newData).subscribe(() => {
      this.refreshTable(this.source);
    });
  }

}
