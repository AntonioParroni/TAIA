import { functions } from "lodash";
import * as moment from "moment";

export function CommonFilterFunction(cell?: any, search?: string): boolean {
    if (cell.value == search || cell === search || search === '') {
      return true;
    } else {
      return false;
    }
}

export function CommonValuePrepareFunction(cell?: any, row?:any) {
    return cell;
}


export function PeopleTableFilterFunction(cell?: any, search?: string): boolean {
  const values: string[] = [];
  cell.forEach(element => {
    values.push(element.name);
  });

  if(values.includes(search)) return true;
  return false;
}

export function DateFilterFunction (value?: any, search?: any) {
  const dateValue = new Date(value);
  const date =  moment(dateValue).format('DD/MM/YYYY');
  return date.includes(search);
}

export function DateTimeFilterFunction (value?: any, search?: any) {
  const dateValue = new Date(value);
  const date = moment(dateValue).format('DD/MM/YYYY HH:mm:ss')
  return date.includes(search);
}