import { createRouter, createWebHistory } from 'vue-router';
import ProductListView from './views/ProductListView.vue';
import LoginView from './views/LoginView.vue';
import RegisterView from './views/RegisterView.vue';
import OrderView from './views/OrderView.vue';

const routes = [
  { path: '/', component: ProductListView },
  { path: '/login', component: LoginView },
  { path: '/register', component: RegisterView },
  { path: '/order', component: OrderView }
];

export default createRouter({
  history: createWebHistory(),
  routes
});
