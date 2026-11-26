using System.Linq;
using Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Player;

namespace World
{
    public class BeachChair : MonoBehaviour
    {
        [SerializeField] private Transform sitPosition;
        
        private bool _won;
        private TextMeshPro _dialoguePrompt;
        private bool _playerIsNearby;
        private bool _hasPinaColada;
        private InventoryManager _inventoryManager;
        
        private void Awake()
        {
            _inventoryManager = FindAnyObjectByType<InventoryManager>();
            _dialoguePrompt = GetComponentInChildren<TextMeshPro>();
            _dialoguePrompt.enabled = false;
        }
        
        private void Update()
        {
            if (Keyboard.current.wKey.wasPressedThisFrame) WinGame(); // For quickly testing WinGame(), comment out when done
            if (!_playerIsNearby) return;

            _hasPinaColada = _inventoryManager.Items.Any(item => item.ItemName == "Pina Colada");
            _dialoguePrompt.enabled = _hasPinaColada;

            if (_hasPinaColada && Keyboard.current.eKey.wasPressedThisFrame)
            {
                WinGame();
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerIsNearby = true;
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerIsNearby = false;
                _dialoguePrompt.enabled = false;
            }
        }
        
        private void WinGame()
        {
            if (_won) return;
            _won = true;
            PlayerController player = FindAnyObjectByType<PlayerController>();
            player.Lock();

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            rb.position = sitPosition.position;
            rb.linearVelocity = Vector2.zero;  // use rb.velocity on older Unity versions
            player.transform.position = sitPosition.position;
        }
    }
}
