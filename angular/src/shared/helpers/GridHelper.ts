import {SortDescriptor} from '@node_modules/@progress/kendo-data-query';
import {
    ColumnComponent,
    DataStateChangeEvent,
    GridComponent,
    GridDataResult,
    PagerSettings,
    SelectableSettings
} from '@node_modules/@progress/kendo-angular-grid';
import * as _ from 'lodash';
import { NgZone} from '@angular/core';
import {take} from 'rxjs/operators';

export class GridHelper {

    resizable = true;
    defaultPageSizes = [5, 10, 25, 50, 100, 250, 500];
    defaultPageSize = 10;
    gridData: GridDataResult;
    isLoading = false;
    pagerSettings: PagerSettings;
    pagerLiteSettings: PagerSettings;
    state: DataStateChangeEvent;
    defaultState: DataStateChangeEvent;
    selectableSettings: SelectableSettings = {mode: 'single', drag: false};
    selectableSettingsCheckboxs: SelectableSettings;
    selectedItem: any[] = [];
    editedRowIndex: number = undefined;
    ngZone: NgZone;

    constructor() {
        this.pagerSettings = {pageSizes: this.defaultPageSizes, buttonCount: 5};
        this.pagerLiteSettings = {pageSizes: false, buttonCount: 3, info: false};
        this.state = {skip: 0, take: this.defaultPageSize, sort: []};
        this.defaultState = {skip: 0, take: this.defaultPageSize, sort: []};
        this.selectableSettings = {mode: 'single', drag: false};
        this.selectableSettingsCheckboxs = {enabled: true, mode: 'multiple', drag: false, checkboxOnly: true};
    }

    showLoadingIndicator(): void {
        setTimeout(() => {
            this.isLoading = true;
        }, 0);
    }

    hideLoadingIndicator(): void {
        setTimeout(() => {
            this.isLoading = false;
        }, 0);
    }

    getSorting(sort?: Array<SortDescriptor>): string {
        let sorting;
        if (sort && sort.length > 0) {
            sorting = sort[0].field;
            if (sort[0].dir === 'asc') {
                sorting += ' ASC';
            } else if (sort[0].dir === 'desc') {
                sorting += ' DESC';
            }
        }
        return sorting;
    }

    shouldResetPaging(state: DataStateChangeEvent): boolean {
        if (!state  /*|| state.sort.length > 0*/) { // if you want to reset after sorting, comment out parameter
            return true;
        }

        return false;
    }

    getRowNumber(sender: GridComponent, dataItem): number {
        return (sender.data as any[]).indexOf(dataItem) + 1;
    }

    addNewRow<TEntity>(sender: GridComponent, value: TEntity, data: TEntity[], formInstance) {
        if (!formInstance.valid) {
            Object.keys(formInstance.controls).forEach(field => {
                const control = formInstance.controls[field];
                control.markAsTouched({onlySelf: true});
            });
            return;
        } else {
            if (this.editedRowIndex !== undefined) {
                this.closeEditor(sender, formInstance);
            }
            const column = sender.columns.filter((item: ColumnComponent) => {
                return item.isVisible === true && item.editable === true;
            })[0];
            data.push(value);
            sender.editCell((data.length - 1), column, value);
            const idx = (data.length - 1);
            this.editedRowIndex = idx;
            this.selectedItem[0] = idx;
        }
    }

    removeSelectedRow<TEntity>(sender: GridComponent, data: TEntity[]) {
        for (let i = 0; i < this.selectedItem.length; i++) {
            const selectedRowIndex = this.selectedItem[i];
            const dataItem = data[selectedRowIndex];
            this.closeEditor(sender, selectedRowIndex);
            _.remove(data, item => item === dataItem);
        }
        if (data.length > 0) {
            this.selectedItem[0] = (data.length - 1);
        } else {
            this.selectedItem[0] = [];
        }
    }

    cellClickHandler({sender, rowIndex, columnIndex, dataItem, isEdited}) {
        if (!isEdited) {
            (sender as GridComponent).editCell(rowIndex, columnIndex, dataItem);
            this.editedRowIndex = rowIndex;
        }
    }

    cellCloseHandler(args: any, formInstance) {
        let {sender, rowIndex, dataItem, column, formGroup} = args;
        formGroup = formInstance;
        if (!formGroup.valid) {
            args.preventDefault();
        } else {
            this.closeEditor(sender, formInstance, rowIndex);
        }
    }

    handelSelectionKeys(args: any) {
        const {dataItem, rowIndex} = args;
        return rowIndex;
    }

    handelNavigation(sender: GridComponent, data, formInstance, canAddNewRow = true) {

        const currentDataItem = sender.activeRow.dataItem;
        const activeRow = sender.activeCell.dataRowIndex;
        const activeColumn = sender.activeCell.colIndex;
        const totalCount = sender.totalCount;
        const visibleColumns = _.filter(sender.columns.toArray(), (item: ColumnComponent) => item.isVisible === true);
        const firstEditableColumn = _.findIndex(visibleColumns, (item: ColumnComponent) => item.editable === true);
        const lastEditableColumn = _.findLastIndex(visibleColumns, (item: ColumnComponent) => item.editable === true);
        const lastRow = (totalCount - 1);

        // create new row
        if (activeRow === lastRow && activeColumn === lastEditableColumn && canAddNewRow) {
            const value = new currentDataItem.constructor();
            this.addNewRow(sender, value, data, formInstance);
        }
        // move to the next cell
        if (activeColumn < lastEditableColumn) {
            let next = 1;
            let nextEditableColumn = visibleColumns[activeColumn + next];
            while ((nextEditableColumn as ColumnComponent).editable === false) {
                next++;
                nextEditableColumn = visibleColumns[next];
            }
            sender.editCell(activeRow, nextEditableColumn, formInstance);
        }
        // move to the next row
        if (activeColumn === lastEditableColumn && activeRow !== lastRow) {
            sender.editCell((activeRow + 1), firstEditableColumn, formInstance);
            this.selectedItem[0] = (activeRow + 1);
        }
    }

    getGridColumnsTitle(sender: GridComponent, startIndex?, endIndex?): string[] {
        return sender.columns.map((column: ColumnComponent) => {
            return column.title;
        }).slice(startIndex, endIndex);
    }

    private closeEditor(grid: GridComponent, formInstance, rowIndex = this.editedRowIndex) {
        if (!formInstance.valid) {
            return false;
        } else {
            grid.closeRow(rowIndex);
            this.editedRowIndex = undefined;
        }
    }

    private fitColumns(grid: GridComponent): void {
        this.ngZone.onStable
            .asObservable()
            .pipe(take(1))
            .subscribe(() => {
                grid.autoFitColumns();
            });
    }
}
