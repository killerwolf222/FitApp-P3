import os
import uuid
from selenium.webdriver.common.by import By
from selenium.webdriver.support.ui import WebDriverWait
from selenium.webdriver.support import expected_conditions as EC


def test_cargar_pagina(navegador):
    assert "FitApp" in navegador.title


def test_login_incorrecto(navegador):
    navegador.find_element(By.ID, "email").send_keys("usuario_inexistente")
    navegador.find_element(By.ID, "password").send_keys("incorrecta123")

    navegador.find_element(By.CSS_SELECTOR, ".login-btn").click()

    mensaje = WebDriverWait(navegador, 10).until(
        EC.visibility_of_element_located((By.ID, "swal2-html-container"))
    )

    assert "Usuario o contraseña incorrectos" in mensaje.text


def test_registro_campos_vacios(navegador):
    navegador.find_element(By.CSS_SELECTOR, ".register-link a").click()

    WebDriverWait(navegador, 10).until(
        EC.visibility_of_element_located((By.ID, "registerName"))
    )

    navegador.find_element(By.CSS_SELECTOR, ".swal2-confirm").click()

    mensaje = WebDriverWait(navegador, 10).until(
        EC.visibility_of_element_located(
            (By.CSS_SELECTOR, ".swal2-validation-message")
        )
    )

    assert "Por favor, completa todos los campos" in mensaje.text


def test_registro_correcto(navegador):
    usuario = "test_" + uuid.uuid4().hex[:8]
    espera = WebDriverWait(navegador, 10)
    navegador.find_element(By.CSS_SELECTOR, ".register-link a").click()

    espera.until(
        EC.visibility_of_element_located((By.ID, "registerName"))
    )

    navegador.find_element(By.ID, "registerName").send_keys("Usuario Prueba")
    navegador.find_element(By.ID, "registerEmail").send_keys(usuario + "@correo.com")
    navegador.find_element(By.ID, "registerUsername").send_keys(usuario)
    navegador.find_element(By.ID, "registerPassword").send_keys("Prueba123")

    navegador.find_element(By.CSS_SELECTOR, ".swal2-confirm").click()

    espera.until(
        EC.text_to_be_present_in_element(
            (By.ID, "swal2-title"), "Cuenta creada con éxito"
        )
    )

    navegador.find_element(By.CSS_SELECTOR, ".swal2-confirm").click()

    espera.until(EC.invisibility_of_element_located(
        (By.CSS_SELECTOR, ".swal2-popup")
    ))

    navegador.find_element(By.ID, "email").send_keys(usuario)
    navegador.find_element(By.ID, "password").send_keys("Prueba123")
    navegador.find_element(By.CSS_SELECTOR, ".login-btn").click()

    espera.until(EC.url_contains("panel.html"))

    assert "panel.html" in navegador.current_url


def test_login_correcto(navegador):
    navegador.find_element(By.ID, "email").send_keys(
        os.environ["FITAPP_TEST_USER"]
    )

    navegador.find_element(By.ID, "password").send_keys(
        os.environ["FITAPP_TEST_PASSWORD"]
    )

    navegador.find_element(By.CSS_SELECTOR, ".login-btn").click()

    WebDriverWait(navegador, 10).until(
        EC.url_contains("panel.html")
    )

    assert "panel.html" in navegador.current_url