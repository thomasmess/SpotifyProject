<template>
  <div v-if="TokenValid === false">
    <div v-if="LoginBool === true" class="register-container">
     <div  class="register-card">
      <div class="header-row">
        <h4>Login</h4>
        <button class="login-btn switch-btn" @click="LoginBool=false">Registrazione</button>
      </div>
      <form @submit.prevent="Login()">
        <div class="form-group">
          <label for="username">Username</label>
          <input 
            id="username"
            type="text" 
            v-model="Username" 
            placeholder="Username..."
            autocomplete="username" 
            />
        </div>
        <div class="form-group">
          <label for="password">Password</label>
          <input  
            id="password" 
            type="password" 
            autocomplete="current-password" 
            v-model="Password"  
            placeholder="Inserisci la tua password..."  
          />
        </div>
          <button class="save-btn" >Accedi</button>
      </form>
    </div>
  </div>
  <div v-if="LoginBool===false"class="register-container">
    <div class="register-card">
      <div class="header-row">
        <h4>Crea un Account</h4>
        <button class="login-btn switch-btn" @click="LoginBool=true">Login</button>
      </div>
      <form @submit.prevent="AddUtente()">
      <div class="form-group">
        <label for="username">Username</label>
        <input 
            id="username"
            type="text" 
            v-model="Username" 
            placeholder="Username..."
            autocomplete="username"  
            />
      </div>
        <div class="form-group">
          <label for="password">Password</label>
          <input  
            id="password" 
            type="password" 
            autocomplete="current-password" 
            v-model="Password"  
            placeholder="Inserisci la tua password..." 
          />
        </div>
          <button class="save-btn">Registrati</button>
      </form>
    </div>
  </div>
  </div>
</template>

<script setup>
import{ref,onMounted} from 'vue'
import { TokenValido } from '@/components/ApiCalls.js';
import { useRouter } from 'vue-router'
const router = useRouter();
const Username = ref("");
const Password = ref("");
const LoginBool = ref (true);
const TokenValid = ref(false);

async function AddUtente () {
    const response = await fetch('/api/Utente/Registrazione',{
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify({
            username: Username.value,
            password: Password.value
        })
    });
    if (response.status === 200){
        LoginBool.value = true;
    }
    else console.error('Error: ' + response.status);
    Username.value="";
    Password.value="";
}
async function Login() {
     const response = await fetch('/api/Utente/Login',{
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Accept': 'application/json'
        },
        body: JSON.stringify({
            username: Username.value,
            password: Password.value
        })
    });
    if (response.status === 200){
        const data = await response.json();
        localStorage.setItem('jwtToken', data.accessToken);
        localStorage.setItem('refreshToken', data.refreshToken);
        window.emitter.emit('success', true);
        router.push('/'); 
    }
    else console.error('Error: ' + response.status);
        Username.value="";
        Password.value="";

}
onMounted(() => {
  TokenValido();
});
</script>

<style scoped>

.register-container {
  display: flex;
  justify-content: center;
  align-items: center;
  width: 100%;
  min-height: 100vh;
  padding: 20px;
  box-sizing: border-box;
}
.register-card {
  width: 100%;
  max-width: 450px;
  background: linear-gradient(135deg, #1c482b, #0d0d0d);
  border: 1px solid rgba(255, 255, 255, 0.1);
  padding: 40px 30px;
  border-radius: 16px;
  color: white;
  box-sizing: border-box;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.5);
}
.header-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
  gap: 12px;
}
.header-row h4 {
  font-size: 28px;
  font-weight: 700;
  margin: 0 0 8px 0;
  letter-spacing: -0.5px;
}
.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 20px;
}

.form-group input {
  background-color: rgba(255, 255, 255, 0.06);
  color: white;
  border: 1px solid whitesmoke;
  border-radius: 8px;
  padding: 14px 16px;
  font-size: 15px;
}

.save-btn {
  background: transparent;
  border: 1px solid #1db954;
  color: #1db954;
  border-radius: 25px;
  padding: 14px;
  font-size: 16px;
  font-weight: 700;
  cursor: pointer;
  margin-top: 10px;
}
.save-btn:hover{
  background: #1db954;
  color: black;
}

.login-btn{
  background: transparent;
  border: 1px solid #1db954;
  color: #1db954;
  border-radius: 20px;
  padding: 8px 16px;
  font-size: 14px;
  font-weight: 700;
  cursor: pointer;
  transition: all 0.2s ease;
}

.login-btn:hover{
  background: #1db954;
  color: black;
}

.switch-btn {
  width: auto;
  margin-top: 0;
  flex-shrink: 0;
}


</style>