import './assets/css/main.css'
import { createApp } from 'vue'
import PrimeVue from 'primevue/config';
import Aura from '@primeuix/themes/aura';
import DataTable from 'primevue/datatable';
import Column from 'primevue/column';
import ColumnGroup from 'primevue/columngroup';   // optional
import Row from 'primevue/row';                   // optional
import { Toolbar } from 'primevue';
import Button from 'primevue/button';


import App from './App.vue'
import router from './router'

import 'devextreme/dist/css/dx.light.css'

import Select from 'primevue/select';

const app = createApp(App)

app.use(PrimeVue, {
    theme: {
        preset: Aura
    }
});
app.component('Select', Select);
app.component('DataTable', DataTable);
app.component('Column', Column);
app.component('ColumnGroup', ColumnGroup);
app.component('Row', Row);
app.component('Toolbar', Toolbar);
app.component('Button', Button);

app.use(router)

app.mount('#app')
