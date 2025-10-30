<template>
  <div>
    <h2>Login</h2>
    <form @submit.prevent="doLogin">
      <input v-model="username" placeholder="Username" />
      <input v-model="password" type="password" placeholder="Password" />
      <button type="submit">Login</button>
    </form>
    <div v-if="error" style="color:red">{{ error }}</div>
    <div v-if="user">Logged in as: {{ user.username }} (Password: {{ user.password }})</div> <!-- Sensitive data exposure -->
  </div>
</template>
<script>
import { login } from '../api';
export default {
  data() {
    return { username: '', password: '', user: null, error: '' };
  },
  methods: {
    async doLogin() {
      this.error = '';
      try {
        const res = await login(this.username, this.password);
        if (res && res.username) {
          this.user = res;
        } else {
          this.error = 'Login failed';
        }
      } catch {
        this.error = 'Error logging in';
      }
    }
  }
};
</script>
