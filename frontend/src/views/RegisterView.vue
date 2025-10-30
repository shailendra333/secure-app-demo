<template>
  <div>
    <h2>Register</h2>
    <form @submit.prevent="doRegister">
      <input v-model="username" placeholder="Username" />
      <input v-model="password" type="password" placeholder="Password" />
      <button type="submit">Register</button>
    </form>
    <div v-if="message">{{ message }}</div>
  </div>
</template>
<script>
import { register } from '../api';
export default {
  data() {
    return { username: '', password: '', message: '' };
  },
  methods: {
    async doRegister() {
      // No input validation
      await register(this.username, this.password);
      this.message = 'Registered (no validation, password stored in plain text)';
    }
  }
};
</script>
